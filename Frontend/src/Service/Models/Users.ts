export class LoginRequest {
  UserInput: string;
  Password: string;
  constructor(userInput: string, password: string) {
    this.UserInput = userInput;
    this.Password = password;
  }
}

export class LoginResponse {
  token: string;
  constructor(token: string) {
    this.token = token;
  }
}
