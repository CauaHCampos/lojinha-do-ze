import { authenticated } from "./gateway";
import { CreateOrderRequest, OrderResponse } from "./types";

export const ordersService = {
  create: (data: CreateOrderRequest) =>
    authenticated.post<OrderResponse>("/api/pedidos", data).then((res) => res.data),

  listByUserId: (userId: number) =>
    authenticated.get<OrderResponse[]>(`/api/pedidos/usuario/${userId}`).then((res) => res.data),

  getById: (id: number) =>
    authenticated.get<OrderResponse>(`/api/pedidos/${id}`).then((res) => res.data),
};
