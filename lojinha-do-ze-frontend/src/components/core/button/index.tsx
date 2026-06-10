import { ButtonHTMLAttributes, ReactNode } from "react";
import classNames from "classnames";
import classes from "./button.module.css";

interface Props extends ButtonHTMLAttributes<HTMLButtonElement> {
  children: ReactNode;
  variant?: "primary" | "secondary" | "outline" | "text";
  isLoading?: boolean;
}

export function Button({
  children,
  className,
  variant = "primary",
  isLoading = false,
  disabled,
  ...props
}: Readonly<Props>) {
  return (
    <button
      className={classNames(
        classes.button,
        classes[variant],
        { [classes.loading]: isLoading },
        className
      )}
      disabled={disabled || isLoading}
      {...props}
    >
      {isLoading ? (
        <span className={classes.spinner} aria-hidden="true" />
      ) : (
        children
      )}
    </button>
  );
}
