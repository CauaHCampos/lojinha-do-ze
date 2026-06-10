"use client";

import { useState, FormEvent } from "react";
import { useAuth } from "../../hook";
import { Input, Button } from "@/components/core";
import Link from "next/link";
import { User, Mail, Lock, ShoppingBag } from "lucide-react";
import classes from "./register-form.module.css";

export function RegisterForm() {
  const { register, isLoading } = useAuth();
  const [nome, setNome] = useState("");
  const [email, setEmail] = useState("");
  const [senha, setSenha] = useState("");
  const [error, setError] = useState<string | null>(null);

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault();
    setError(null);

    if (!nome || !email || !senha) {
      setError("Por favor, preencha todos os campos.");
      return;
    }

    try {
      await register({ nome, email, senha });
    } catch (err: any) {
      setError(err.message || "Erro ao tentar registrar.");
    }
  };

  return (
    <div className={classes.card}>
      <header className={classes.header}>
        <div className={classes.logo}>
          <ShoppingBag size={28} />
          <h1>Lojinha do Zé</h1>
        </div>
        <p>Crie sua conta para aproveitar a melhor experiência de compra</p>
      </header>

      <form onSubmit={handleSubmit} className={classes.form}>
        {error && <div className={classes.errorBanner}>{error}</div>}

        <div className={classes.inputGroup}>
          <User size={18} className={classes.inputIcon} />
          <Input
            type="text"
            placeholder="Seu nome completo"
            value={nome}
            onChange={(e) => setNome(e.target.value)}
            disabled={isLoading}
            label="Nome Completo"
            id="nome"
          />
        </div>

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
            placeholder="Crie uma senha forte"
            value={senha}
            onChange={(e) => setSenha(e.target.value)}
            disabled={isLoading}
            label="Senha"
            id="senha"
          />
        </div>

        <Button type="submit" isLoading={isLoading} className={classes.submitBtn}>
          Criar Conta
        </Button>
      </form>

      <footer className={classes.footer}>
        <p>
          Já possui conta? <Link href="/login">Faça Login</Link>
        </p>
      </footer>
    </div>
  );
}
