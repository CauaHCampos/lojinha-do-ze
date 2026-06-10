import { ReactNode } from "react";
import classNames from "classnames";
import classes from "./badge.module.css";

interface Props {
  children: ReactNode;
  variant?: "success" | "warning" | "error" | "info" | "neutral";
}

export function Badge({ children, variant = "neutral" }: Readonly<Props>) {
  return (
    <span className={classNames(classes.badge, classes[variant])}>
      {children}
    </span>
  );
}
