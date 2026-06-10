import { ReactNode, useEffect } from "react";
import { X } from "lucide-react";
import classNames from "classnames";
import classes from "./modal.module.css";

interface Props {
  isOpen: boolean;
  onClose: () => void;
  title: string;
  children: ReactNode;
  size?: "sm" | "md" | "lg";
}

export function Modal({
  isOpen,
  onClose,
  title,
  children,
  size = "md",
}: Readonly<Props>) {
  useEffect(() => {
    if (isOpen) {
      document.body.style.overflow = "hidden";
    } else {
      document.body.style.overflow = "";
    }
    return () => {
      document.body.style.overflow = "";
    };
  }, [isOpen]);

  if (!isOpen) return null;

  return (
    <div className={classes.overlay} onClick={onClose} role="dialog" aria-modal="true">
      <div
        className={classNames(classes.modal, classes[size])}
        onClick={(e) => e.stopPropagation()}
      >
        <header className={classes.header}>
          <h2>{title}</h2>
          <button className={classes.closeBtn} onClick={onClose} aria-label="Fechar">
            <X size={20} />
          </button>
        </header>
        <div className={classes.content}>{children}</div>
      </div>
    </div>
  );
}
