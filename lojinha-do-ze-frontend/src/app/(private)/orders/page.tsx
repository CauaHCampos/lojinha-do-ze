"use client";

import { useEffect } from "react";
import { OrdersHistory } from "@/features/checkout";
import { changePageTitle } from "@/utils/SEO";

export default function OrdersPage() {
  useEffect(() => {
    changePageTitle("Meus Pedidos");
  }, []);

  return <OrdersHistory />;
}
