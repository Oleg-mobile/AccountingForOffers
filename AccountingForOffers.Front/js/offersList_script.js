import offersService from './offersService.js';

class Offer {
	constructor(model, mark, supplierId) {
		this.model = model;
		this.mark = mark;
		this.supplierId = supplierId;
	}
}

const offerList = document.querySelector('#offerList');
const supplierList = document.querySelector('#supplierList');
const mark = document.querySelector('#markInput');
const model = document.querySelector('#modelInput');
const supplier = document.querySelector('#supplierInput');
const offersCount = document.querySelector('#offersCount');

const condition = document.querySelector('#searchInput');

//Обновление списка офферов
const listRenew = (arr) => {
	offerList.innerHTML = '';
	for (let i of arr.offers) {
		offerList.insertAdjacentHTML(
			'beforeend',
			`<li>${i.id} - ${i.mark} - ${i.model} - ${i.supplier} - ${i.registrationDate}</li>`
		);
	}
	offersCount.textContent = 'Всего записей ' + arr.offersCount;
};

//Обновление списка поставщиков
const listSuppliersRenew = (arr) => {
	supplierList.innerHTML = '';
	for (let i of arr) {
		supplierList.insertAdjacentHTML(
			'beforeend',
			`<li>${i.name} - ${i.offersCount}</li>`
		);
	}
};

// Выгрузка списка офферов из БД
const initOffers = () => {
	offersService.getOffers(condition.value).then((offers) => {
		listRenew(offers);
	});
};

// Выгрузка списка поставщиков из БД
const initSuppliers = () => {
	offersService.getSuppliers(condition.value).then((suppliers) => {
		listSuppliersRenew(suppliers);
	});
};

initOffers();
initSuppliers();

// Добавление оффера
const add = (model, mark, supplier) => {
	if (model.value.trim() === '') {
		alert('Вы не ввели модель');
		return;
	}

	if (mark.value === '') {
		alert('Вы не ввели марку');
		return;
	}

	if (supplier.value.trim() === '') {
		alert('Вы не ввели id поставщика');
		return;
	}

	const offer = new Offer(model.value, mark.value, parseInt(supplier.value));

	offersService.create(offer).then(() => {
		initOffers();
		initSuppliers();
	});
};

document.querySelector('#add').addEventListener('click', (e) => {
	e.preventDefault();
	add(model, mark, supplier);
});
document.querySelector('#find').addEventListener('click', (e) => {
	e.preventDefault();
	initOffers();
});
