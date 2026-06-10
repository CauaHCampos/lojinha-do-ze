"use client";

import { useState, FormEvent } from "react";
import { useAuth } from "../../hook";
import { Input, Button } from "@/components/core";
import Link from "next/link";
import { Mail, Lock, ShoppingBag } from "lucide-react";
import classes from "./login-form.module.css";

export function LoginForm() {
  const { login, isLoading } = useAuth();
  const [email, setEmail] = useState("");
  const [senha, setSenha] = useState("");
  const [error, setError] = useState<string | null>(null);

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault();
    setError(null);

    if (!email || !senha) {
      setError("Por favor, preencha todos os campos.");
      return;
    }

    try {
      await login({ email, senha });
    } catch (err: any) {
      setError(err.message || "Erro desconhecido ao tentar logar.");
    }
  };

  return (
    <div className={classes.card}>
      <header className={classes.header}>
        <div className={classes.logo}>
          <ShoppingBag size={28} />
          <h1>Lojinha do Zé</h1>
        </div>
        <p>Acesse sua conta para concluir compras e acompanhar pedidos</p>
      </header>

      <form onSubmit={handleSubmit} className={classes.form}>
        {error && <div className={classes.errorBanner}>{error}</div>}

        <div className={classes.inputGroup}>
          <Mail size={18} className={classes.inputIcon} />
          <Input
            type="email"
            placeholder="Seu email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            disabled={isLoading}
            label="Email"
            id="email"
          />
        </div>

        <div className={classes.inputGroup}>
          <Lock size={18} className={classes.inputIcon} />
          <Input
            type="password"
            placeholder="Sua senha"
            value={senha}
            onChange={(e) => setSenha(e.target.value)}
            disabled={isLoading}
            label="Senha"
            id="senha"
          />
        </div>

        <Button type="submit" isLoading={isLoading} className={classes.submitBtn}>
          Entrar na Conta
        </Button>
      </form>

      <footer className={classes.footer}>
        <p>
          Não tem uma conta? <Link href="/register">Cadastre-se</Link>
        </p>
      </footer>
    </div>
  );
}
