import { authenticated } from "./gateway";
import { PaymentRequest, PaymentResponse } from "./types";

export const paymentsService = {
  process: (data: PaymentRequest) =>
    authenticated.post<PaymentResponse>("/api/pagamentos", data).then((res) => res.data),
};
