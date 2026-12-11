/** Base URL of the backend API. Server-side only (read from the API_URL env var). */
export const API_BASE =
  (process.env.API_URL ?? "http://localhost:5080").replace(/\/+$/, "") + "/api/v1";
