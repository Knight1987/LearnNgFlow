export interface CreateCustomer {
  firstName: string;
  lastName: string;
  email: string;
  phone?: string | null;
}

export interface Customer extends CreateCustomer {
  id: number;
  createdAtUtc: string;
  createdBy: string;
}

export interface Credentials {
  username: string;
  password: string;
}

export interface AuthResponse {
  token: string;
  username: string;
  expiresAtUtc: string;
}
