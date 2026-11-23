import "../../../assets/Icons/css/all.css";
import "./TextInput.css";
import { useState } from "react";

function ContainerForUsernameOrEmail() {
  return (
    <div className="Comtainer-login">
      <i className="fa-solid fa-user"></i>
      <input type="text" placeholder="Username or Email" />
    </div>
  );
}

function ContainerForPassword() {
  const [showPassword, SetShowPassword] = useState(false);
  return (
    <div className="Comtainer-login">
      <i className="fa-solid fa-lock"></i>
      <input type={showPassword ? "text" : "password"} placeholder="Password" />
      <i
        className={`password-toggle fa-solid ${showPassword ? "fa-eye-slash" : "fa-eye"}`}
        onClick={() => SetShowPassword(!showPassword)}
      ></i>
    </div>
  );
}

function ContainerForLogin() {
  return (
    <div
      style={{
        width: "80%",
        display: "flex",
        alignItems: "center",
        flexDirection: "column",
        margin: "1rem",
        gap: "12px",
      }}
    >
      <ContainerForUsernameOrEmail />
      <ContainerForPassword />
    </div>
  );
}

export default ContainerForLogin;
