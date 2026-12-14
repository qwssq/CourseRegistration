const state = { courses: [], filter: "all", query: "", selectedCourse: null, expandedCourseId: null };
const grid = document.querySelector("#course-grid");
const emptyState = document.querySelector("#empty-state");
const loadError = document.querySelector("#load-error");
const dialog = document.querySelector("#register-dialog");
const form = document.querySelector("#register-form");
const nameInput = document.querySelector("#student-name");
const formError = document.querySelector("#form-error");
const submitButton = document.querySelector("#submit-registration");
let toastTimer;

const dateFormatter = new Intl.DateTimeFormat("ru-RU", { day: "numeric", month: "long", year: "numeric" });
const shortDateFormatter = new Intl.DateTimeFormat("ru-RU", { day: "numeric", month: "short" });

function showToast(message, isError = false) {
  const toast = document.querySelector("#toast");
  toast.textContent = message;
  toast.classList.toggle("toast-error", isError);
  toast.classList.add("is-visible");
  window.clearTimeout(toastTimer);
  toastTimer = window.setTimeout(() => toast.classList.remove("is-visible"), 3400);
}

function formatDate(value, short = false) {
  const date = new Date(value);
  return Number.isNaN(date.valueOf()) ? "Дата уточняется" : (short ? shortDateFormatter : dateFormatter).format(date);
}

function isUpcoming(course) {
  return new Date(course.startDate).getTime() > Date.now();
}

function courseCategory(name) {
  const value = name.toLowerCase();
  if (value.includes("sql") || value.includes("данн")) return { label: "Данные", icon: "⌗" };
  if (value.includes("asp") || value.includes("web")) return { label: "Разработка", icon: "{ }" };
  if (value.includes("c#") || value.includes("csharp")) return { label: "Программирование", icon: "C#" };
  return { label: "Обучение", icon: "✳" };
}

function visibleCourses() {
  const query = state.query.trim().toLocaleLowerCase("ru-RU");
  return state.courses.filter(course => {
    const matchesQuery = !query || course.name.toLocaleLowerCase("ru-RU").includes(query);
    const matchesFilter = state.filter === "all"
      || (state.filter === "available" && course.freePlaces > 0 && isUpcoming(course))
      || (state.filter === "upcoming" && isUpcoming(course));
    return matchesQuery && matchesFilter;
  });
}

function renderStats() {
  document.querySelector("#stat-courses").textContent = state.courses.length;
  document.querySelector("#stat-places").textContent = state.courses.reduce((sum, course) => sum + course.freePlaces, 0);
  document.querySelector("#stat-enrolled").textContent = state.courses.reduce((sum, course) => sum + course.enrolledCount, 0);
  document.querySelector("#count-all").textContent = state.courses.length;
}

function createCourseCard(course, index) {
  const category = courseCategory(course.name);
  const full = course.freePlaces <= 0;
  const started = !isUpcoming(course);
  const progress = course.capacity > 0 ? Math.min(100, Math.round(course.enrolledCount / course.capacity * 100)) : 0;
  const card = document.createElement("article");
  card.className = "course-card";
  card.innerHTML = `
    <div class="course-art">
      <span class="course-status ${full ? "status-full" : ""}">${started ? "Стартовал" : full ? "Мест нет" : "Идёт запись"}</span>
      <span class="course-art-mark" aria-hidden="true"></span>
      <span class="course-art-index">КУРС / ${String(index + 1).padStart(2, "0")}</span>
    </div>
    <div class="course-body">
      <div class="course-meta"><span></span><span>Старт ${formatDate(course.startDate, true)}</span></div>
      <h3 class="course-title"></h3>
      <div class="course-date"><span aria-hidden="true">◷</span> Начало занятий — ${formatDate(course.startDate)}</div>
      <div class="capacity-row"><span>Занято мест</span><strong>${course.enrolledCount} из ${course.capacity}</strong></div>
      <div class="capacity-track" role="progressbar" aria-label="Занятые места" aria-valuenow="${progress}" aria-valuemin="0" aria-valuemax="100"><div class="capacity-fill ${progress >= 80 ? "is-high" : ""}" style="width:${progress}%"></div></div>
      <div class="course-actions"><button class="button button-dark register-button" type="button" ${full || started ? "disabled" : ""}>${started ? "Курс начался" : full ? "Мест нет" : "Записаться"}<span aria-hidden="true">↗</span></button><button class="button button-light roster-button" type="button" aria-expanded="false">Участники</button></div>
      <div class="enrollment-list" hidden></div>
    </div>`;
  card.querySelector(".course-art-mark").textContent = category.icon;
  card.querySelector(".course-meta span:first-child").textContent = category.label;
  card.querySelector(".course-title").textContent = course.name;
  card.querySelector(".register-button").addEventListener("click", () => openRegistration(course));
  card.querySelector(".roster-button").addEventListener("click", event => toggleEnrollments(course, card, event.currentTarget));
  return card;
}

function renderCourses() {
  const courses = visibleCourses();
  grid.replaceChildren(...courses.map(createCourseCard));
  const isEmpty = courses.length === 0;
  emptyState.hidden = !isEmpty;
  grid.hidden = isEmpty;
}

async function loadCourses() {
  grid.hidden = false;
  emptyState.hidden = true;
  loadError.hidden = true;
  grid.innerHTML = '<div class="loading-card"><span class="loader"></span> Загружаем курсы…</div>';
  try {
    const response = await fetch("/api/courses", { headers: { Accept: "application/json" } });
    if (!response.ok) throw new Error("Не удалось получить список курсов.");
    state.courses = await response.json();
    renderStats();
    renderCourses();
  } catch (error) {
    grid.hidden = true;
    loadError.hidden = false;
    console.error(error);
  }
}

function openRegistration(course) {
  state.selectedCourse = course;
  document.querySelector("#dialog-course-title").textContent = course.name;
  document.querySelector("#dialog-course-date").textContent = `Начало занятий — ${formatDate(course.startDate)}`;
  formError.hidden = true;
  nameInput.value = "";
  dialog.showModal();
  window.setTimeout(() => nameInput.focus(), 50);
}

async function toggleEnrollments(course, card, button) {
  const panel = card.querySelector(".enrollment-list");
  if (state.expandedCourseId === course.id && !panel.hidden) {
    panel.hidden = true;
    button.setAttribute("aria-expanded", "false");
    state.expandedCourseId = null;
    return;
  }
  state.expandedCourseId = course.id;
  button.setAttribute("aria-expanded", "true");
  panel.hidden = false;
  panel.innerHTML = '<h4>Участники курса</h4><p class="enrollment-empty">Загружаем список…</p>';
  try {
    const response = await fetch(`/api/courses/${course.id}/enrollments`, { headers: { Accept: "application/json" } });
    if (!response.ok) throw new Error("Не удалось загрузить список.");
    const enrollments = await response.json();
    panel.replaceChildren();
    const heading = document.createElement("h4");
    heading.textContent = `Участники · ${enrollments.length}`;
    panel.append(heading);
    if (enrollments.length === 0) {
      const empty = document.createElement("p");
      empty.className = "enrollment-empty";
      empty.textContent = "Пока никто не записался. Будь первым!";
      panel.append(empty);
    } else {
      const list = document.createElement("ul");
      enrollments.forEach(enrollment => {
        const item = document.createElement("li");
        item.textContent = enrollment.studentName;
        list.append(item);
      });
      panel.append(list);
    }
  } catch (error) {
    panel.innerHTML = '<h4>Участники курса</h4><p class="enrollment-empty">Не удалось загрузить список.</p>';
    console.error(error);
  }
}

document.querySelectorAll(".filter-tab").forEach(button => button.addEventListener("click", () => {
  document.querySelector(".filter-tab.is-active")?.classList.remove("is-active");
  button.classList.add("is-active");
  state.filter = button.dataset.filter;
  renderCourses();
}));

document.querySelector("#course-search").addEventListener("input", event => {
  state.query = event.target.value;
  renderCourses();
});

document.querySelector("#reset-filters").addEventListener("click", () => {
  state.filter = "all";
  state.query = "";
  document.querySelector("#course-search").value = "";
  document.querySelector(".filter-tab.is-active")?.classList.remove("is-active");
  document.querySelector('[data-filter="all"]').classList.add("is-active");
  renderCourses();
});

document.querySelector("#retry-load").addEventListener("click", loadCourses);
document.querySelector(".dialog-close").addEventListener("click", () => dialog.close());
dialog.addEventListener("click", event => { if (event.target === dialog) dialog.close(); });

form.addEventListener("submit", async event => {
  event.preventDefault();
  if (!state.selectedCourse || !form.reportValidity()) return;
  submitButton.disabled = true;
  submitButton.firstChild.textContent = "Отправляем… ";
  formError.hidden = true;
  try {
    const response = await fetch(`/api/courses/${state.selectedCourse.id}/enrollments`, {
      method: "POST",
      headers: { "Content-Type": "application/json", Accept: "application/json" },
      body: JSON.stringify({ studentName: nameInput.value.trim() })
    });
    const result = response.status === 204 ? null : await response.json().catch(() => null);
    if (!response.ok) {
      const detail = result?.detail || result?.title || "Не получилось записаться. Попробуй ещё раз.";
      throw new Error(detail);
    }
    dialog.close();
    showToast("Готово! Ты записан на курс ✳");
    await loadCourses();
  } catch (error) {
    formError.textContent = error.message;
    formError.hidden = false;
  } finally {
    submitButton.disabled = false;
    submitButton.innerHTML = 'Записаться <span aria-hidden="true">↗</span>';
  }
});

loadCourses();
