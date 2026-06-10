import axios from "axios";

const baseURL = process.env.NEXT_PUBLIC_API_URL || "http://localhost:5079";

const unauthenticated = axios.create({
  baseURL,
  headers: {
    "Content-Type": "application/json",
  },
});

const authenticated = axios.create({
  baseURL,
  headers: {
    "Content-Type": "application/json",
  },
});

authenticated.interceptors.request.use(
  (config) => {
    if (typeof window !== "undefined") {
      const token = localStorage.getItem("token");
      if (token) {
        config.headers.Authorization = `Bearer ${token}`;
      }
    }
    return config;
  },
  (error) => Promise.reject(error)
);

export { unauthenticated, authenticated };
