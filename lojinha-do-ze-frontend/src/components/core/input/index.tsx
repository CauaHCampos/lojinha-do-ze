import { InputHTMLAttributes, forwardRef } from "react";
import classNames from "classnames";
import classes from "./input.module.css";

interface Props extends InputHTMLAttributes<HTMLInputElement> {
  label?: string;
  error?: string;
}

export const Input = forwardRef<HTMLInputElement, Props>(
  ({ label, error, className, id, ...props }, ref) => {
    return (
      <div className={classNames(classes.wrapper, className)}>
        {label && (
          <label htmlFor={id} className={classes.label}>
            {label}
          </label>
        )}
        <input
          ref={ref}
          id={id}
          className={classNames(classes.input, { [classes.hasError]: !!error })}
          {...props}
        />
        {error && <span className={classes.error}>{error}</span>}
      </div>
    );
  }
);

Input.displayName = "Input";
