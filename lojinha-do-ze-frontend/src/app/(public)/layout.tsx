"use client";

import { ReactNode } from "react";
import { useAuth } from "@/features/auth";
import { useCart, CartSidebar } from "@/features/cart";
import { ShoppingCart, LogOut, User as UserIcon, History, ShoppingBag, MapPin, Clock } from "lucide-react";
import Link from "next/link";
import classes from "./layout.module.css";

function Navbar() {
  const { user, isAuthenticated, logout } = useAuth();
  const { setCartOpen, cartCount } = useCart();

  return (
    <header className={classes.headerWrapper}>
      {/* Top Bar */}
      <div className={classes.topBar}>
        <div className={classes.topBarContainer}>
          <div className={classes.deliveryInfo}>
            <MapPin size={14} className={classes.topIcon} />
            <span>Entregar em: <strong>Centro - Brusque SC</strong></span>
          </div>
          <div className={classes.topLinks}>
            <div className={classes.infoItem}>
              <Clock size={14} className={classes.topIcon} />
              <span>Seg a Sáb: 8h às 20h</span>
            </div>
            <span className={classes.divider}>|</span>
            <a href="https://wa.me/5547999999999" target="_blank" rel="noopener noreferrer">💬 WhatsApp: (47) 99999-9999</a>
            <span className={classes.divider}>|</span>
            <a href="#ajuda">Ajuda</a>
          </div>
        </div>
      </div>

      {/* Main Navbar */}
      <nav className={classes.navbar}>
        <div className={classes.navContainer}>
          <Link href="/" className={classes.logo}>
            <ShoppingBag size={26} className={classes.logoIcon} />
            <span className={classes.logoText}>
              Mercadinho<span className={classes.logoHighlight}>.Zé</span>
            </span>
          </Link>

          <div className={classes.navMenu}>
            <Link href="/" className={classes.menuItemActive}>
              Ofertas
            </Link>
            <a href="#hortifruti" className={classes.menuItem}>
              Hortifruti
            </a>
            <a href="#açougue" className={classes.menuItem}>
              Açougue
            </a>
            <a href="#padaria" className={classes.menuItem}>
              Padaria
            </a>
            <a href="#bebidas" className={classes.menuItem}>
              Bebidas
            </a>
            <a href="#limpeza" className={classes.menuItem}>
              Limpeza
            </a>
            <a href="#ofertas" className={classes.menuItemPromo}>
              🔥 Ofertas da Semana
            </a>
          </div>

          <div className={classes.actions}>
            {isAuthenticated && user ? (
              <div className={classes.profileMenu}>
                <span className={classes.userName}>
                  Olá, <strong>{user.nome.split(" ")[0]}</strong>
                </span>
                <Link href="/orders" className={classes.navLink} title="Meus Pedidos">
                  <History size={20} />
                  <span>Pedidos</span>
                </Link>
                <button
                  onClick={logout}
                  className={classes.logoutBtn}
                  title="Sair da Conta"
                >
                  <LogOut size={20} />
                </button>
              </div>
            ) : (
              <Link href="/login" className={classes.loginBtn}>
                <UserIcon size={18} />
                <span>Entrar</span>
              </Link>
            )}

            <button
              onClick={() => setCartOpen(true)}
              className={classes.cartTrigger}
              aria-label="Abrir Carrinho"
            >
              <ShoppingCart size={22} />
              {cartCount > 0 && <span className={classes.badge}>{cartCount}</span>}
            </button>
          </div>
        </div>
      </nav>
    </header>
  );
}

export default function PublicLayout({ children }: { children: ReactNode }) {
  return (
    <div className={classes.layoutWrapper}>
      <Navbar />
      <main className={classes.mainContent}>{children}</main>
      <CartSidebar />
      <footer className={classes.footer}>
        <p>© {new Date().getFullYear()} Lojinha do Zé.</p>
      </footer>
    </div>
  );
}
