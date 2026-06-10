import { authService } from "./auth";
import { productsService } from "./products";
import { ordersService } from "./orders";
import { paymentsService } from "./payments";

const services = {
  auth: authService,
  products: productsService,
  orders: ordersService,
  payments: paymentsService,
};

export default services;
export * from "./types";
export * from "./gateway";
