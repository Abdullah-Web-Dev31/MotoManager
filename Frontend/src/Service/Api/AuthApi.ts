import { LoginRequest } from "../Models/Users";
import { LoginResponse } from "../Models/Users";

export async function login(data: LoginRequest): Promise<LoginResponse> {
  const url = new URL("https://localhost:7063/api/Auth/Login");

  const response = await fetch(url, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(data),
  });

  if (response.status === 400) {
    throw Error("Invalid Request please check your input");
  }

  if (response.status >= 500) {
    throw Error("Something went wrong. Please try again later");
  }

  if (response.status === 401) {
    throw Error("Invalid username/password");
  }
  if (!response.ok) {
    throw Error("An error occured");
  }

  return await response.json();
}
