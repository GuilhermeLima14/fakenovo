import { LoginForm } from "@/components/LoginForm";

export default function LoginPage() {
  return (
    <div className="flex flex-col lg:flex-row w-[calc(100vw-2rem)] h-[calc(100vh-2rem)] mx-auto">
      <div className="hidden lg:block lg:w-1/2 relative">
        <img
          src="/login-image.avif"
          alt="Historic bank building"
          className="w-full h-full object-cover absolute inset-0 rounded-s-lg"
        />
      </div>

      <div className="w-full lg:w-1/2 flex flex-col justify-center bg-background px-6 py-12 sm:px-12 lg:px-16 xl:px-24 box-border">
        <div className="w-full max-w-sm mx-auto">
          <div className="flex items-center gap-4 mb-8">
            <img
              src="ubs-icon-dark.png"
              alt="UBS Logo"
              className="h-25 w-auto"
            />
            <div className="flex flex-col text-left leading-none">
              <p className="font-logo text-5xl font-bold text-red-500">
                UBS
              </p>
              <p className="font-logo text-5xl font-bold text-red-500">
                Watchdog
              </p>
            </div>
          </div>

          <div className="text-left mb-4">
            <h1 className="text-2xl font-semibold text-foreground mb-2">Login to your Account</h1>
            <p className="text-muted-foreground text-sm">Real-time transaction monitoring and compliance</p>
          </div>

          <LoginForm />

          {/* <p className="text-center text-sm text-muted-foreground mt-12">
            Not Registered Yet?{" "}
            <a href="#" className="text-primary hover:underline">
              Create an account
            </a>
          </p> */}
        </div>
      </div>

    </div>
  )
}
