export interface User {
  id: string;
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber?: string;
  licenseNumber?: string;
  specialization?: string;
  userType: UserType;
  createdAt: Date;
  lastLoginAt?: Date;
  isActive: boolean;
}

export enum UserType {
  Patient = 0,
  Doctor = 1,
  Admin = 2
}

export interface CreateUserDto {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
  phoneNumber?: string;
  licenseNumber?: string;
  specialization?: string;
  userType: UserType;
}

export interface LoginDto {
  email: string;
  password: string;
  rememberMe: boolean;
}

export interface AuthResult {
  token: string;
  refreshToken: string;
  expiresAt: Date;
  user: User;
}
