import "./LoginPage.css";
import motorcycleLogo from "../../assets/Icons/motorcycle-logo-traced.svg";
import ContainerForLogin from "./Components/TextInput";
import "../LoginPage/Components/Btns.css";
import type React from "react";
import { useState } from "react";
import { login } from "../../Service/Api/AuthApi.ts";
import { LoginRequest, LoginResponse } from "../../Service/Models/Users.ts";

function LoginPage() {
  const [value, setValue] = useState({ UserInput: "", Password: "" });
  const [msgValue, setMsg] = useState("");
  return (
    <form
      onSubmit={(e: React.SubmitEvent<HTMLFormElement>) => {
        e.preventDefault();

        Request(value.UserInput, value.Password);
      }}
      className="login-Card"
    >
      <img src={motorcycleLogo} alt="MotorManager Logo" />
      <div
        style={{
          display: "flex",
          gap: "5px",
          justifyContent: "center",
          alignItems: "center",
          flexDirection: "column",
        }}
      >
        <p className="title">
          Motorcicle<span>System</span>
        </p>
        <p>Sign in to your account</p>
        <ErrorMessage msg={msgValue} />
      </div>

      <ContainerForLogin
        inputUser={value.UserInput}
        HandleInputChane={HandleUSerInputChange}
        Password={value.Password}
        HandlePasswordChane={HandlePasswordChange}
      />
      <Remember_Forgot />
      <button onClick={() => {}} type="submit" className="login-btn">
        Log in <i className="fa-solid fa-arrow-right"></i>
      </button>
      <div className="one-line-hr">
        <hr />
        or
        <hr />
      </div>
      <button className="Create-new-btn">
        <i className="fa-solid fa-user-plus"></i> Create a new account
      </button>
    </form>
  );

  function HandleUSerInputChange(v: string) {
    setValue({ ...value, UserInput: v.trim() });
  }

  function HandlePasswordChange(v: string) {
    setValue({ ...value, Password: v.trim() });
  }

  async function Request(userName: string, password: string) {
    const req: LoginRequest = new LoginRequest(userName, password);
    let Response: LoginResponse;
    try {
      Response = await login(req);
      localStorage.setItem("token", Response.token);
      setMsg(Response.token);
    } catch (e) {
      if (e instanceof Error) setMsg(e.message);
      else {
        setMsg("An unexpted error occured");
      }
      return;
    }
  }
}

export default LoginPage;

function Remember_Forgot() {
  return (
    <div className="record-remmeber-forgot">
      <span>
        <input type="checkbox" /> Remember me
      </span>

      <a href="">Forgot Password?</a>
    </div>
  );
}

function ErrorMessage({ msg }: { msg: string }) {
  if (msg === null || msg === "") return <></>;
  else {
    return <p className="error-message">{msg}</p>;
  }
}
