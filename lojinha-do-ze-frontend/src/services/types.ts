export interface AuthRequest {
  email: string;
  senha?: string;
  password?: string; // fallback
}

export interface RegisterRequest {
  nome: string;
  email: string;
  senha?: string;
  password?: string; // fallback
}

export interface AuthResponse {
  token: string;
  usuarioId: number;
  nome: string;
  email: string;
}

export interface Product {
  id: number;
  nome: string;
  descricao: string;
  preco: number;
  quantidadeEstoque: number;
  ativo: boolean;
  imagemUrl?: string;
  image?: string; // client-only local mock image representation
}

export interface PagedProductsResponse {
  totalCount: number;
  page: number;
  pageSize: number;
  itens: Product[];
}

export interface CreateProductRequest {
  nome: string;
  descricao: string;
  preco: number;
  quantidadeEstoque: number;
}

export interface OrderItemRequest {
  produtoId: number;
  quantidade: number;
}

export interface CreateOrderRequest {
  usuarioId: number;
  itens: OrderItemRequest[];
}

export interface OrderItemResponse {
  id: number;
  produtoId: number;
  quantidade: number;
  precoUnitario: number;
  nome?: string; // UI friendly product name representation
}

export interface OrderResponse {
  id: number;
  usuarioId: number;
  valorTotal: number;
  status: string; // 'Pendente', 'Pago', etc.
  criadoEm: string;
  itens: OrderItemResponse[];
}

export interface PaymentRequest {
  pedidoId: number;
}

export interface PaymentResponse {
  id: number;
  pedidoId: number;
  valor: number;
  statusPagamento: string; // 'Aprovado', 'Recusado'
  criadoEm: string;
}
