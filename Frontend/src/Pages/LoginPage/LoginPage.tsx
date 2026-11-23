import "./LoginPage.css";
import motorcycleLogo from "../../assets/Icons/motorcycle-logo-traced.svg";
import ContainerForLogin from "./Components/TextInput";
import "../LoginPage/Components/Btns.css";
import type React from "react";
function LoginPage() {
  return (
    <form
      onSubmit={(e: React.SubmitEvent<HTMLFormElement>) => {
        e.preventDefault();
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
      </div>
      <ContainerForLogin />
      <Remember_Forgot />
      <button type="submit" className="login-btn">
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
