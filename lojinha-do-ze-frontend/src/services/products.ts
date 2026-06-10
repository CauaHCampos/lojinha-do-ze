import { unauthenticated, authenticated } from "./gateway";
import { Product, CreateProductRequest, PagedProductsResponse } from "./types";

export const productsService = {
  list: (page = 1, pageSize = 12) =>
    unauthenticated
      .get<PagedProductsResponse>("/api/produtos", {
        params: { page, pageSize },
      })
      .then((res) => res.data),

  getById: (id: number) =>
    unauthenticated.get<Product>(`/api/produtos/${id}`).then((res) => res.data),

  create: (data: CreateProductRequest) =>
    authenticated.post<Product>("/api/produtos", data).then((res) => res.data),
};
