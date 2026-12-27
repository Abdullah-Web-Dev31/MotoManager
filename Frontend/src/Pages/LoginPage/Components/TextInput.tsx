import "../../../assets/Icons/css/all.css";
import "./TextInput.css";
import { useState } from "react";

function ContainerForUsernameOrEmail(props: {
  userInput: string;
  C_HandleInputChane: (value: string) => void;
}) {
  return (
    <div className="Comtainer-login">
      <i className="fa-solid fa-user"></i>
      <input
        onChange={(e) => {
          props.C_HandleInputChane(e.target.value.trim());
        }}
        value={props.userInput}
        type="text"
        placeholder="Username or Email"
      />
    </div>
  );
}

function ContainerForPassword(prop: {
  password: string;
  C_HandlePasswordChane: (value: string) => void;
}) {
  const [showPassword, SetShowPassword] = useState(false);
  return (
    <div className="Comtainer-login">
      <i className="fa-solid fa-lock"></i>
      <input
        value={prop.password}
        onChange={(e) => {
          prop.C_HandlePasswordChane(e.target.value.trim());
        }}
        type={showPassword ? "text" : "password"}
        placeholder="Password"
      />
      <i
        className={`password-toggle fa-solid ${showPassword ? "fa-eye-slash" : "fa-eye"}`}
        onClick={() => SetShowPassword(!showPassword)}
      ></i>
    </div>
  );
}

function ContainerForLogin(Prop: {
  inputUser: string;
  HandleInputChane: (value: string) => void;
  Password: string;
  HandlePasswordChane: (value: string) => void;
}) {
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
      <ContainerForUsernameOrEmail
        userInput={Prop.inputUser}
        C_HandleInputChane={Prop.HandleInputChane}
      />
      <ContainerForPassword
        password={Prop.Password}
        C_HandlePasswordChane={Prop.HandlePasswordChane}
      />
    </div>
  );
}

export default ContainerForLogin;
