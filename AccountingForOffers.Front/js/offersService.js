class OffersService {
	constructor() {
		this.url = 'https://localhost:7239/api/offer';
	}

	async getOffers(key) {
		let rezult = null;
		await axios
			.get(this.url + '/GetOffers', {
				params: {
					key,
				},
			})
			.then(function (response) {
				rezult = response.data;
			})
			.catch(function (error) {
				console.log(error);
			})
			.finally(function () {
				// выполняется всегда
			});
		return rezult;
	}

	async create(offerDto) {
		await axios
			.post(this.url + '/CreateOffer', offerDto)
			.then(function (response) {})
			.catch(function (error) {
				console.log(error);
			})
			.finally(function () {
				// выполняется всегда
			});
	}

	async getSuppliers() {
		let rezult = null;
		await axios
			.get(this.url + '/GetPopularSuppliers', {})
			.then(function (response) {
				rezult = response.data;
			})
			.catch(function (error) {
				console.log(error);
			})
			.finally(function () {
				// выполняется всегда
			});
		return rezult;
	}
}

export default new OffersService();
