export interface User {
  userId?: number;
  userName: string;
  email: string;
  password?: string;
  phoneNumber?: number;
  role?: string;
}

export interface CreateUser {
  userName: string;
  email: string;
  phoneNumber: number;
}