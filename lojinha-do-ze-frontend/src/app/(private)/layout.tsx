"use client";

import { ReactNode, useEffect } from "react";
import { useAuth } from "@/features/auth";
import { useRouter } from "next/navigation";
import PublicLayout from "../(public)/layout";

export default function PrivateLayout({ children }: { children: ReactNode }) {
  const { isAuthenticated, isLoading } = useAuth();
  const router = useRouter();

  useEffect(() => {
    if (!isLoading && !isAuthenticated) {
      router.push("/login");
    }
  }, [isAuthenticated, isLoading, router]);

  if (isLoading) {
    return (
      <div style={{ display: "flex", justifyContent: "center", alignItems: "center", minHeight: "100vh" }}>
        <p>Carregando perfil...</p>
      </div>
    );
  }

  if (!isAuthenticated) return null;

  return <PublicLayout>{children}</PublicLayout>;
}
