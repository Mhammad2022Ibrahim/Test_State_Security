const carData = document.getElementById('car-data');
const cars = carData ? JSON.parse(carData.textContent) : [];
const now = new Date();

document.getElementById('EntranceDate').value = now.toISOString().split('T')[0];
document.getElementById('EntranceTime').value = now.toTimeString().slice(0, 5);

function fillCarFields(numberCar) {
    const car = cars.find(item => item.numberCar === numberCar);
    if (!car) return;

    document.getElementById('TypeCar').value = car.typeCar;
    document.getElementById('ColorCar').value = car.colorCar;
    document.getElementById('DriverFullName').value = car.driverFullName;
    document.getElementById('DarkWindow').checked = car.darkWindow;
}

document.getElementById('NumberCar')?.addEventListener('change', function () {
    fillCarFields(this.value);
});

document.getElementById('CarSelect')?.addEventListener('change', function () {
    document.getElementById('NumberCar').value = this.value;
    fillCarFields(this.value);
});
