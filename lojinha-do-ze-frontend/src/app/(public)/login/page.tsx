"use client";

import { useEffect } from "react";
import { LoginForm } from "@/features/auth";
import { changePageTitle } from "@/utils/SEO";
import classes from "./page.module.css";

export default function LoginPage() {
  useEffect(() => {
    changePageTitle("Entrar na Conta");
  }, []);

  return (
    <div className={classes.container}>
      <LoginForm />
    </div>
  );
}
