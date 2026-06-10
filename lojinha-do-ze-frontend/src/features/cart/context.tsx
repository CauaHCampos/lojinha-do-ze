"use client";

import { createContext } from "react";
import { Product } from "@/services/types";

export interface CartItem {
  product: Product;
  quantity: number;
}

export interface CartContextData {
  items: CartItem[];
  addToCart: (product: Product, quantity?: number) => void;
  removeFromCart: (productId: number) => void;
  updateQuantity: (productId: number, quantity: number) => void;
  clearCart: () => void;
  isCartOpen: boolean;
  setCartOpen: (open: boolean) => void;
  cartTotal: number;
  cartCount: number;
}

export const CartContext = createContext<CartContextData>({} as CartContextData);
