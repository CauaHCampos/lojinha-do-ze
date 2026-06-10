"use client";

import { PropsWithChildren, useEffect, useMemo, useState } from "react";
import { CartContext, CartItem } from "./context";
import { Product } from "@/services/types";

export function CartProvider({ children }: Readonly<PropsWithChildren>) {
  const [items, setItems] = useState<CartItem[]>([]);
  const [isCartOpen, setCartOpen] = useState(false);

  // Load cart from LocalStorage on mount
  useEffect(() => {
    const saved = localStorage.getItem("cart");
    if (saved) {
      try {
        setItems(JSON.parse(saved));
      } catch (e) {
        console.error("Erro ao ler carrinho do LocalStorage", e);
      }
    }
  }, []);

  // Save cart to LocalStorage when changed
  const saveCart = (newItems: CartItem[]) => {
    setItems(newItems);
    localStorage.setItem("cart", JSON.stringify(newItems));
  };

  const addToCart = (product: Product, quantity = 1) => {
    const existing = items.find((item) => item.product.id === product.id);
    let newItems: CartItem[];

    if (existing) {
      newItems = items.map((item) =>
        item.product.id === product.id
          ? { ...item, quantity: item.quantity + quantity }
          : item
      );
    } else {
      newItems = [...items, { product, quantity }];
    }

    saveCart(newItems);
    setCartOpen(true); // Open cart panel automatically
  };

  const removeFromCart = (productId: number) => {
    const newItems = items.filter((item) => item.product.id !== productId);
    saveCart(newItems);
  };

  const updateQuantity = (productId: number, quantity: number) => {
    if (quantity <= 0) {
      removeFromCart(productId);
      return;
    }
    const newItems = items.map((item) =>
      item.product.id === productId ? { ...item, quantity } : item
    );
    saveCart(newItems);
  };

  const clearCart = () => {
    saveCart([]);
  };

  const cartTotal = useMemo(() => {
    return items.reduce((acc, item) => acc + item.product.preco * item.quantity, 0);
  }, [items]);

  const cartCount = useMemo(() => {
    return items.reduce((acc, item) => acc + item.quantity, 0);
  }, [items]);

  const providerValues = useMemo(
    () => ({
      items,
      addToCart,
      removeFromCart,
      updateQuantity,
      clearCart,
      isCartOpen,
      setCartOpen,
      cartTotal,
      cartCount,
    }),
    [items, isCartOpen, cartTotal, cartCount]
  );

  return (
    <CartContext.Provider value={providerValues}>
      {children}
    </CartContext.Provider>
  );
}
