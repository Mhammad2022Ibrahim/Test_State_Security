const employeeData = document.getElementById('employee-data');
const employees = employeeData ? JSON.parse(employeeData.textContent) : [];
const dayDate = document.getElementById('DayDate');

if (dayDate) dayDate.value = new Date().toISOString().split('T')[0];

function fillEmployeeFields(code) {
    const employee = employees.find(item => item.code == code);
    if (!employee) return;

    document.getElementById('FirstName').value = employee.firstName;
    document.getElementById('LastName').value = employee.lastName;
    document.getElementById('Department').value = employee.department;

    const rank = document.getElementById('Retba');
    if (rank) rank.value = employee.retba;
}

document.getElementById('Code')?.addEventListener('change', function () {
    fillEmployeeFields(this.value);
});

document.getElementById('CodeSelect')?.addEventListener('change', function () {
    document.getElementById('Code').value = this.value;
    fillEmployeeFields(this.value);
});
