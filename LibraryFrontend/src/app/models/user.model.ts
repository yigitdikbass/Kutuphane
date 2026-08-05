export interface User {
  id: number;
  email: string;
  role: string;
}

export interface TokenResponse {
  token: string; // JWT token döneceği için bu model hayat kurtarır
}