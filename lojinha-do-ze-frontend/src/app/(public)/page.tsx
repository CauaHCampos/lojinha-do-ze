"use client";

import { useEffect } from "react";
import { ProductList } from "@/features/catalog";
import { changePageTitle } from "@/utils/SEO";
import classes from "./page.module.css";

export default function CatalogPage() {
  useEffect(() => {
    changePageTitle("Catálogo de Produtos");
  }, []);

  return (
    <div className={classes.container}>
      {/* Banner Principal */}
      <header className={classes.hero}>
        <div className={classes.heroContent}>
          <span className={classes.heroTag}>🔥 OFERTAS DA SEMANA</span>
          <h1 className={classes.heroTitle}>Sua feira fresquinha, direto na sua casa</h1>
          <p className={classes.heroDescription}>
            Frutas selecionadas, verduras fresquinhas, açougue premium e muito mais com descontos de até 30% e entrega em minutos.
          </p>
          <div className={classes.heroActions}>
            <a href="#produtos" className={classes.heroBtnPrimary}>
              Comprar Agora
            </a>
            <a href="#produtos" className={classes.heroBtnSecondary}>
              Ver Encarte
            </a>
          </div>
        </div>
        <div className={classes.heroImageWrapper}>
          <img
            src="/market_hero_banner.png"
            alt="Supermercado Online"
            className={classes.heroImage}
          />
        </div>
      </header>

      {/* Seção de Categorias */}
      <section className={classes.categoriesSection}>
        <h2 className={classes.sectionTitle}>Compre por Categoria</h2>
        <div className={classes.categoriesGrid}>
          <a href="#hortifruti" className={classes.categoryCard}>
            <span className={classes.categoryEmoji}>🍎</span>
            <span className={classes.categoryName}>Hortifruti</span>
          </a>
          <a href="#açougue" className={classes.categoryCard}>
            <span className={classes.categoryEmoji}>🥩</span>
            <span className={classes.categoryName}>Açougue</span>
          </a>
          <a href="#padaria" className={classes.categoryCard}>
            <span className={classes.categoryEmoji}>🍞</span>
            <span className={classes.categoryName}>Padaria</span>
          </a>
          <a href="#bebidas" className={classes.categoryCard}>
            <span className={classes.categoryEmoji}>🥤</span>
            <span className={classes.categoryName}>Bebidas</span>
          </a>
          <a href="#laticinios" className={classes.categoryCard}>
            <span className={classes.categoryEmoji}>🥛</span>
            <span className={classes.categoryName}>Laticínios</span>
          </a>
          <a href="#limpeza" className={classes.categoryCard}>
            <span className={classes.categoryEmoji}>🧼</span>
            <span className={classes.categoryName}>Limpeza</span>
          </a>
          <a href="#higiene" className={classes.categoryCard}>
            <span className={classes.categoryEmoji}>🧻</span>
            <span className={classes.categoryName}>Higiene</span>
          </a>
          <a href="#mercearia" className={classes.categoryCard}>
            <span className={classes.categoryEmoji}>🍫</span>
            <span className={classes.categoryName}>Mercearia</span>
          </a>
          <a href="#congelados" className={classes.categoryCard}>
            <span className={classes.categoryEmoji}>❄️</span>
            <span className={classes.categoryName}>Congelados</span>
          </a>
        </div>
      </section>

      {/* Grid de Produtos */}
      <div id="produtos" className={classes.catalogSection}>
        <div className={classes.sectionHeader}>
          <h2 className={classes.sectionTitle}>🔥 Ofertas da Semana</h2>
          <p className={classes.sectionSubtitle}>Os melhores preços e produtos fresquinhos para o seu lar</p>
        </div>
        <ProductList />
      </div>
    </div>
  );
}
