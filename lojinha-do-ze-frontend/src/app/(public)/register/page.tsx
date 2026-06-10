"use client";

import { useEffect } from "react";
import { RegisterForm } from "@/features/auth";
import { changePageTitle } from "@/utils/SEO";
import classes from "../login/page.module.css";

export default function RegisterPage() {
  useEffect(() => {
    changePageTitle("Criar Conta");
  }, []);

  return (
    <div className={classes.container}>
      <RegisterForm />
    </div>
  );
}
