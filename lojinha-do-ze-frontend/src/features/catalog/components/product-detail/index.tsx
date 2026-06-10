"use client";

import { useState } from "react";
import { Product } from "@/services/types";
import { Modal, Button } from "@/components/core";
import { useCart } from "@/features/cart";
import { Plus, Minus, ShoppingCart } from "lucide-react";
import classes from "./product-detail.module.css";

interface Props {
  product: Product;
  isOpen: boolean;
  onClose: () => void;
}

export function ProductDetail({ product, isOpen, onClose }: Readonly<Props>) {
  const { addToCart } = useCart();
  const [quantity, setQuantity] = useState(1);

  const handleAdd = () => {
    addToCart(product, quantity);
    onClose();
  };

  return (
    <Modal isOpen={isOpen} onClose={onClose} title={product.nome} size="md">
      <div className={classes.detailGrid}>
        {product.image && (
          <div className={classes.imageWrapper}>
            <img src={product.image} alt={product.nome} className={classes.img} />
          </div>
        )}

        <div className={classes.info}>
          <p className={classes.price}>R$ {product.preco.toFixed(2)}</p>
          <div className={classes.stockInfo}>
            <span>Disponível em estoque: </span>
            <strong>{product.quantidadeEstoque} unidades</strong>
          </div>

          <p className={classes.desc}>{product.descricao}</p>

          <div className={classes.actionRow}>
            <div className={classes.quantitySelector}>
              <button
                onClick={() => setQuantity((q) => Math.max(1, q - 1))}
                aria-label="Diminuir"
              >
                <Minus size={16} />
              </button>
              <span>{quantity}</span>
              <button
                onClick={() => setQuantity((q) => q + 1)}
                aria-label="Aumentar"
              >
                <Plus size={16} />
              </button>
            </div>

            <Button onClick={handleAdd} className={classes.cartBtn}>
              <ShoppingCart size={18} style={{ marginRight: 8 }} />
              Adicionar ao Carrinho - R$ {(product.preco * quantity).toFixed(2)}
            </Button>
          </div>
        </div>
      </div>
    </Modal>
  );
}
