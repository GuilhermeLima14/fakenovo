import {  expect, test } from "vitest"
import { render } from "vitest-browser-react"
import { userEvent } from "vitest/browser"
import { LoginForm } from '../../src/components/LoginForm';
import { MemoryRouter } from "react-router";


test("renders login form fields", async () => {
  const screen = await render(<MemoryRouter><LoginForm /></MemoryRouter>)

  const emailInput = screen.getByLabelText("Email")
  const passwordInput = screen.getByLabelText("Password")
  const rememberMeCheckbox = screen.getByRole("checkbox")
  const submitButton = screen.getByRole("button", { name: "Login" })

  expect(emailInput).toBeTruthy()
  expect(passwordInput).toBeTruthy()
  expect(rememberMeCheckbox).toBeTruthy()
  expect(submitButton).toBeTruthy()
})

test("fills and submits login form", async () => {
  const screen = await render(<MemoryRouter><LoginForm /></MemoryRouter>)
  const user = userEvent.setup()

  const emailInput = screen.getByLabelText("Email")
  const passwordInput = screen.getByLabelText("Password")
  const rememberMeCheckbox = screen.getByRole("checkbox")
  const submitButton = screen.getByRole("button", { name: "Login" })

  await user.type(emailInput, "test@example.com")
  await user.type(passwordInput, "123456")
  await user.click(rememberMeCheckbox)
  await user.click(submitButton)

  const emailInputElement = emailInput.element() as HTMLInputElement
  const passwordInputElement = passwordInput.element() as HTMLInputElement
  const rememberMeCheckboxElement = rememberMeCheckbox.element() as HTMLElement

  expect(emailInputElement.value).toBe("test@example.com")
  expect(passwordInputElement.value).toBe("123456")
  expect(rememberMeCheckboxElement.getAttribute("aria-checked")).toBe("true")
})

test("does not submit invalid form", async () => {
  const screen = await render(<MemoryRouter><LoginForm /></MemoryRouter>)
  const user = userEvent.setup()

  const emailInput = screen.getByLabelText("Email")
  const passwordInput = screen.getByLabelText("Password")
  const submitButton = screen.getByRole("button", { name: "Login" })

  await user.click(submitButton)

  const emailElement = emailInput.element() as HTMLElement
  const passwordElement = passwordInput.element() as HTMLElement

  expect(emailElement.classList.contains("border-destructive")).toBe(true)
  expect(passwordElement.classList.contains("border-destructive")).toBe(true)
})

