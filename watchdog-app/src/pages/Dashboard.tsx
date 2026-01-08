import { Button } from "@/components/ui/button";
import { useAuthStore } from "../stores/useAuthStore";

export default function DashboardPage() {
  const logout = useAuthStore((state) => state.logout);
  return (
    <>
      <Button onClick={logout}>Logout</Button>
    </>
  )
}
