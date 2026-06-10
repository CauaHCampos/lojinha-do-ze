"use client";

import { PropsWithChildren, useEffect, useMemo, useState } from "react";
import { AuthContext } from "./context";
import services, { AuthRequest, RegisterRequest } from "@/services";
import { useRouter } from "next/navigation";

export function AuthProvider({ children }: Readonly<PropsWithChildren>) {
  const [user, setUser] = useState<any | null>(null);
  const [token, setToken] = useState<string | null>(null);
  const [isLoading, setLoading] = useState(true);
  const router = useRouter();

  useEffect(() => {
    const savedToken = localStorage.getItem("token");
    const savedUser = localStorage.getItem("user");

    if (savedToken && savedUser) {
      try {
        setToken(savedToken);
        setUser(JSON.parse(savedUser));
      } catch (e) {
        console.error("Erro ao carregar dados do usuário", e);
      }
    }
    setLoading(false);
  }, []);

  const login = async (data: AuthRequest) => {
    try {
      setLoading(true);
      const res = await services.auth.login(data);
      const { token: userToken, ...userData } = res;

      localStorage.setItem("token", userToken);
      localStorage.setItem("user", JSON.stringify(userData));

      setToken(userToken);
      setUser(userData);
      router.push("/");
    } catch (error: any) {
      throw new Error(error.response?.data?.mensagem || "Falha ao realizar login.");
    } finally {
      setLoading(false);
    }
  };

  const register = async (data: RegisterRequest) => {
    try {
      setLoading(true);
      const res = await services.auth.register(data);
      const { token: userToken, ...userData } = res;

      localStorage.setItem("token", userToken);
      localStorage.setItem("user", JSON.stringify(userData));

      setToken(userToken);
      setUser(userData);
      router.push("/");
    } catch (error: any) {
      throw new Error(error.response?.data?.mensagem || "Falha ao realizar registro.");
    } finally {
      setLoading(false);
    }
  };

  const logout = () => {
    localStorage.removeItem("token");
    localStorage.removeItem("user");
    setToken(null);
    setUser(null);
    router.push("/login");
  };

  const providerValues = useMemo(
    () => ({
      user,
      token,
      isAuthenticated: !!token,
      isLoading,
      login,
      register,
      logout,
    }),
    [user, token, isLoading]
  );

  return (
    <AuthContext.Provider value={providerValues}>
      {children}
    </AuthContext.Provider>
  );
}
