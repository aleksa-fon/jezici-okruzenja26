const studentForm = document.getElementById("student-form");
const studentsTableBody = document.getElementById("students-table-body");

studentForm.addEventListener("submit", function (event) {
    event.preventDefault();

    const studentNameInput = document.getElementById("student-name");
    const studyYearInput = document.getElementById("study-year");
    const departmentInput = document.getElementById("department");
    const enrollmentDateInput = document.getElementById("enrollment-date");
    const isBudgetInput = document.getElementById("is-budget");

    const studentName = studentNameInput.value.trim();
    const studyYear = studyYearInput.value;
    const department = departmentInput.value;
    const enrollmentDate = enrollmentDateInput.value;
    const isBudget = isBudgetInput.checked ? "Da" : "Ne";

    if (studentName === "" || studyYear === "" || department === "" || enrollmentDate === "") {
        return;
    }

    const newRow = document.createElement("tr");

    const nameCell = document.createElement("td");
    nameCell.textContent = studentName;

    const studyYearCell = document.createElement("td");
    studyYearCell.textContent = studyYear;

    const departmentCell = document.createElement("td");
    departmentCell.textContent = department;

    const enrollmentDateCell = document.createElement("td");
    enrollmentDateCell.textContent = enrollmentDate;

    const isBudgetCell = document.createElement("td");
    isBudgetCell.textContent = isBudget;

    newRow.appendChild(nameCell);
    newRow.appendChild(studyYearCell);
    newRow.appendChild(departmentCell);
    newRow.appendChild(enrollmentDateCell);
    newRow.appendChild(isBudgetCell);

    studentsTableBody.appendChild(newRow);

    studentForm.reset();
});
