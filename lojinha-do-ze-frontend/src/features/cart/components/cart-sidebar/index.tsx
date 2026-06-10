"use client";

import { useCart } from "../../hook";
import { X, Trash2, Plus, Minus, ShoppingBag } from "lucide-react";
import { Button } from "@/components/core";
import Link from "next/link";
import classNames from "classnames";
import classes from "./cart-sidebar.module.css";
import { useEffect } from "react";

export function CartSidebar() {
  const {
    items,
    isCartOpen,
    setCartOpen,
    updateQuantity,
    removeFromCart,
    cartTotal,
    cartCount,
  } = useCart();

  useEffect(() => {
    if (isCartOpen) {
      document.body.style.overflow = "hidden";
    } else {
      document.body.style.overflow = "";
    }
    return () => {
      document.body.style.overflow = "";
    };
  }, [isCartOpen]);

  return (
    <div
      className={classNames(classes.overlay, { [classes.isOpen]: isCartOpen })}
      onClick={() => setCartOpen(false)}
    >
      <div
        className={classNames(classes.sidebar, { [classes.isOpen]: isCartOpen })}
        onClick={(e) => e.stopPropagation()}
      >
        <header className={classes.header}>
          <div className={classes.titleWrapper}>
            <ShoppingBag size={22} className={classes.icon} />
            <h2>Seu Carrinho</h2>
            <span className={classes.count}>({cartCount})</span>
          </div>
          <button
            className={classes.closeBtn}
            onClick={() => setCartOpen(false)}
            aria-label="Fechar Carrinho"
          >
            <X size={22} />
          </button>
        </header>

        <div className={classes.itemsList}>
          {items.length === 0 ? (
            <div className={classes.emptyState}>
              <ShoppingBag size={48} className={classes.emptyIcon} />
              <p>Seu carrinho está vazio.</p>
              <Button variant="outline" onClick={() => setCartOpen(false)}>
                Continuar Comprando
              </Button>
            </div>
          ) : (
            items.map((item) => (
              <div key={item.product.id} className={classes.item}>
                {item.product.image && (
                  <img
                    src={item.product.image}
                    alt={item.product.nome}
                    className={classes.productImg}
                  />
                )}
                <div className={classes.details}>
                  <h3>{item.product.nome}</h3>
                  <p className={classes.price}>
                    R$ {item.product.preco.toFixed(2)}
                  </p>

                  <div className={classes.actions}>
                    <div className={classes.quantitySelector}>
                      <button
                        onClick={() =>
                          updateQuantity(item.product.id, item.quantity - 1)
                        }
                        aria-label="Diminuir"
                      >
                        <Minus size={14} />
                      </button>
                      <span>{item.quantity}</span>
                      <button
                        onClick={() =>
                          updateQuantity(item.product.id, item.quantity + 1)
                        }
                        aria-label="Aumentar"
                      >
                        <Plus size={14} />
                      </button>
                    </div>

                    <button
                      className={classes.removeBtn}
                      onClick={() => removeFromCart(item.product.id)}
                      aria-label="Remover item"
                    >
                      <Trash2 size={16} />
                    </button>
                  </div>
                </div>
              </div>
            ))
          )}
        </div>

        {items.length > 0 && (
          <footer className={classes.footer}>
            <div className={classes.summary}>
              <span>Subtotal:</span>
              <span className={classes.totalAmount}>
                R$ {cartTotal.toFixed(2)}
              </span>
            </div>

            <Link href="/checkout">
              <Button
                className={classes.checkoutBtn}
                onClick={() => setCartOpen(false)}
              >
                Finalizar Compra
              </Button>
            </Link>
          </footer>
        )}
      </div>
    </div>
  );
}
