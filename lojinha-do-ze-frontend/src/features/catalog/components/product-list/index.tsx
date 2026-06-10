"use client";

import { useState } from "react";
import { useQuery } from "@tanstack/react-query";
import services from "@/services";
import { mockProducts } from "../../mock-products";
import { Product } from "@/services/types";
import { Button } from "@/components/core";
import { useCart } from "@/features/cart";
import { Search, ShoppingCart, Eye } from "lucide-react";
import Skeleton from "react-loading-skeleton";
import "react-loading-skeleton/dist/skeleton.css";
import { ProductDetail } from "../product-detail";
import classes from "./product-list.module.css";

export function ProductList() {
  const [searchTerm, setSearchTerm] = useState("");
  const [selectedProduct, setSelectedProduct] = useState<Product | null>(null);
  const { addToCart } = useCart();

  const { data: products, isLoading } = useQuery<Product[]>({
    queryKey: ["products"],
    queryFn: async () => {
      const response = await services.products.list(1, 12);
      const list = response?.itens || [];
      return list.map((item, index) => ({
        ...item,
        image: item.imagemUrl || mockProducts[index % mockProducts.length].image,
      }));
    },
  });

  const filteredProducts = products?.filter((product) =>
    product.nome.toLowerCase().includes(searchTerm.toLowerCase())
  );

  const getWeight = (name: string, id: number) => {
    if (name.includes("500g")) return "500g";
    if (name.includes("1kg")) return "1kg";
    if (name.includes("Café")) return "500g";
    if (name.includes("Mel")) return "350g";
    if (name.includes("Queijo")) return "400g";
    return id % 2 === 0 ? "1kg" : "1 unidade";
  };

  return (
    <section className={classes.section}>
      <header className={classes.searchHeader}>
        <div className={classes.searchWrapper}>
          <Search className={classes.searchIcon} size={20} />
          <input
            type="text"
            placeholder="Buscar hortifruti, bebidas, mercearia..."
            value={searchTerm}
            onChange={(e) => setSearchTerm(e.target.value)}
            className={classes.searchInput}
          />
        </div>
      </header>

      {isLoading ? (
        <div className={classes.grid}>
          {Array.from({ length: 6 }).map((_, i) => (
            <div key={i} className={classes.cardSkeleton}>
              <Skeleton height={200} borderRadius={12} />
              <Skeleton height={24} style={{ marginTop: 12 }} />
              <Skeleton height={18} width="60%" />
              <Skeleton height={32} width="40%" style={{ marginTop: 16 }} />
            </div>
          ))}
        </div>
      ) : (
        <div className={classes.grid}>
          {filteredProducts && filteredProducts.length > 0 ? (
            filteredProducts.map((product) => (
              <article key={product.id} className={classes.card}>
                <div className={classes.imageWrapper}>
                  {product.image && (
                    <img
                      src={product.image}
                      alt={product.nome}
                      className={classes.img}
                      loading="lazy"
                    />
                  )}
                  <span className={classes.discountBadge}>-25%</span>
                  <div className={classes.hoverActions}>
                    <button
                      className={classes.viewBtn}
                      onClick={() => setSelectedProduct(product)}
                      title="Ver Detalhes"
                    >
                      <Eye size={20} />
                    </button>
                  </div>
                </div>

                <div className={classes.body}>
                  <div className={classes.metaRow}>
                    <span className={classes.weight}>
                      {getWeight(product.nome, product.id)}
                    </span>
                    <div className={classes.rating}>
                      <span className={classes.stars}>★</span>
                      <span className={classes.ratingValue}>4.9</span>
                    </div>
                  </div>

                  <h3 className={classes.name}>{product.nome}</h3>
                  <p className={classes.desc} title={product.descricao}>
                    {product.descricao}
                  </p>

                  <div className={classes.priceSection}>
                    <div className={classes.priceWrapper}>
                      <span className={classes.oldPrice}>
                        De R$ {(product.preco * 1.25).toFixed(2)}
                      </span>
                      <span className={classes.price}>
                        Por R$ {product.preco.toFixed(2)}
                      </span>
                    </div>
                  </div>

                  <div className={classes.footer}>
                    <Button
                      variant="primary"
                      onClick={() => addToCart(product)}
                      className={classes.cartBtn}
                    >
                      <ShoppingCart size={16} style={{ marginRight: 6 }} />
                      Adicionar
                    </Button>
                  </div>
                </div>
              </article>
            ))
          ) : (
            <div className={classes.noResults}>
              <p>Nenhum produto encontrado para "{searchTerm}"</p>
            </div>
          )}
        </div>
      )}

      {selectedProduct && (
        <ProductDetail
          product={selectedProduct}
          isOpen={!!selectedProduct}
          onClose={() => setSelectedProduct(null)}
        />
      )}
    </section>
  );
}
