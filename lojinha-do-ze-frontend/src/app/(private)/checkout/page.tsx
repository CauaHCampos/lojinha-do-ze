"use client";

import { useEffect } from "react";
import { CheckoutWizard } from "@/features/checkout";
import { changePageTitle } from "@/utils/SEO";

export default function CheckoutPage() {
  useEffect(() => {
    changePageTitle("Finalizar Compra");
  }, []);

  return <CheckoutWizard />;
}
