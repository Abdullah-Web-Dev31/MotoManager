export class LoginRequest {
  UserInput: string;
  PasswordHash: string;
  constructor(userInput: string, password: string) {
    this.UserInput = userInput;
    this.PasswordHash = password;
  }
}

export class LoginResponse {
  token: string;
  constructor(token: string) {
    this.token = token;
  }
}
