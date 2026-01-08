import { z } from "zod"

export const LoginSchema = z.object({
  email: z.email(),
  password: z.string().min(6, "Password must be at least 6 characters long"),
  rememberMe: z.boolean(),
})

export type LoginSchema = z.infer<typeof LoginSchema>
