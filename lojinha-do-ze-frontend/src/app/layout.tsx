import type { Metadata } from "next";
import "./globals.css";
import { QueryProvider } from "@/providers/QueryProvider";
import { AuthProvider } from "@/features/auth";
import { CartProvider } from "@/features/cart";

export const metadata: Metadata = {
  title: "Lojinha do Zé - E-Commerce Artesanal",
  description: "Os melhores produtos artesanais e gourmet selecionados especialmente para você.",
};

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
    <html lang="pt-BR">
      <body>
        <QueryProvider>
          <AuthProvider>
            <CartProvider>
              {children}
            </CartProvider>
          </AuthProvider>
        </QueryProvider>
      </body>
    </html>
  );
}
