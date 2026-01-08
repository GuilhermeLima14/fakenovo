import { create } from "zustand"
import { persist } from "zustand/middleware"


type AuthState = {
  isAuthenticated: boolean
  login: (email: string, password: string) => boolean
  logout: () => void
}

const MOCK_USER = {
  email: "admin@ubs.com",
  password: "admin123",
}

export const useAuthStore = create(
  persist<AuthState>(
    (set) => ({
      isAuthenticated: false,

      login: (email, password) => {
        if (
          email === MOCK_USER.email &&
          password === MOCK_USER.password
        ) {
          set({ isAuthenticated: true })
          return true
        }

        return false
      },

      logout: () => set({ isAuthenticated: false }),
    }),
    {
      name: "auth",
    }
  )
)
