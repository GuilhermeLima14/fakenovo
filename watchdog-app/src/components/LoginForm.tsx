import { Button } from "@/components/ui/button"
import { Checkbox } from "@/components/ui/checkbox"
import { Input } from "@/components/ui/input"
import { Label } from "@/components/ui/label"
import { LoginSchema } from "@/schemas/LoginSchema"
import { useAuthStore } from "@/stores/useAuthStore"
import { zodResolver } from "@hookform/resolvers/zod"
import { useState } from "react"
import { Controller, useForm } from "react-hook-form"
import { useNavigate } from "react-router"

export function LoginForm() {
  const login = useAuthStore((s) => s.login)
  const [isLoading, setIsLoading] = useState(false)

  const navigate = useNavigate()

  const { register, handleSubmit, control, formState: { errors }, setError } = useForm<LoginSchema>({
    defaultValues: {
      rememberMe: false,
    },
    resolver: zodResolver(LoginSchema),
  });

  const onSubmit = async (data: LoginSchema) => {
    setIsLoading(true)
    const success = login(data.email, data.password)
    await new Promise((resolve) => setTimeout(resolve, 1200));
    setIsLoading(false)

    if (!success) {
      setError("email", {
        type: "manual",
        message: "Login failed. Double-check your credentials",
      })
      return
    }
    navigate("/dashboard", { replace: true })
  }

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="space-y-5">
      <div className="space-y-2">
        <Label htmlFor="email" className="text-muted-foreground text-sm">
          Email {errors.email && (
            <span className="flex text-destructive font-bold">
              {`(${errors.email.message})`}
            </span>
          )}
        </Label>
        <Input
          id="email"
          type="text"
          placeholder="example@domain.com"
          className={`h-11 border-border bg-card ${errors.email ? "border-destructive" : ""}`}
          {...register("email")}
        />
      </div>

      <div className="space-y-2">
        <Label htmlFor="password" className="text-muted-foreground text-sm ">
          Password {errors.password && (
            <span className="flex text-destructive font-bold">
              {`(${errors.password.message})`}
            </span>
          )}
        </Label>
        <Input
          id="password"
          type="password"
          placeholder="••••••••••••••"
          className={`h-11 border-border bg-card ${errors.password ? "border-destructive" : ""}`}
          {...register("password")}
        />
      </div>

      <div className="flex items-center justify-between">
        <div className="flex items-center gap-2">
          <Controller
            name="rememberMe"
            control={control}
            render={({ field }) => (
              <Checkbox
                checked={field.value}
                onCheckedChange={field.onChange}
                id="remember"
              />
            )}
          />
          <Label htmlFor="remember" className="text-sm text-muted-foreground cursor-pointer">
            Remember Me
          </Label>
        </div>
        <a href="#" className="text-sm text-primary hover:underline">
          Forgot Password?
        </a>
      </div>

      <Button
        type="submit"
        className={`w-full h-11 bg-primary hover:bg-primary/90 text-primary-foreground font-bold ${isLoading ? "opacity-50 cursor-not-allowed" : ""}`}
      >
        Login
      </Button>
    </form>


  )
}
