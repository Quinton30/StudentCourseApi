const list = document.querySelector("#courses");
const status = document.querySelector("#status");
const search = document.querySelector("#search");
const refresh = document.querySelector("#refresh");
let courses = [];

function render() {
  const query = search.value.trim().toLowerCase();
  const filtered = courses.filter(course =>
    (course.code + " " + course.title).toLowerCase().includes(query));
  list.replaceChildren();
  for (const course of filtered) {
    const row = document.createElement("tr");
    for (const value of [course.code, course.title, course.instructor, course.credits]) {
      const cell = document.createElement("td");
      cell.textContent = value;
      row.appendChild(cell);
    }
    list.appendChild(row);
  }
  document.querySelector("#count").textContent = courses.length;
  document.querySelector("#credits").textContent = courses.reduce((sum, c) => sum + c.credits, 0);
  status.classList.remove("error");
  status.textContent = filtered.length ? "Showing " + filtered.length + " of " + courses.length + " courses." : "No matching courses.";
}

async function loadCourses() {
  refresh.disabled = true;
  search.disabled = true;
  status.classList.remove("error");
  status.textContent = "Loading courses…";
  try {
    const response = await fetch("/api/courses");
    if (!response.ok) throw new Error("HTTP " + response.status);
    courses = await response.json();
    render();
    search.disabled = false;
  } catch (error) {
    status.classList.add("error");
    status.textContent = "Unable to load courses: " + error.message + ". Select Refresh courses to retry.";
  } finally {
    refresh.disabled = false;
  }
}

refresh.addEventListener("click", loadCourses);
search.addEventListener("input", render);
loadCourses();
