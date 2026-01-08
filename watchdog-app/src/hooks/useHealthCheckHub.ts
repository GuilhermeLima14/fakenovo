import { useEffect, useState } from "react";
import { HubConnectionState } from "@microsoft/signalr";
import { healthHubConnection } from "../signalr/HealthCheckHub";

export function useHealthHub() {
  const [healthy, setHealthy] = useState<string | null>(null);

  const registerHealthHandler = () => {
    healthHubConnection.on("HealthStatus", (status: string) => {
          setHealthy(status);
        });
  }
  useEffect(() => {
    const startConnection = async () => {
      try {
        registerHealthHandler()

        healthHubConnection.onreconnecting(() => {
          setHealthy("Unhealthy")
        })

        healthHubConnection.onreconnected(async () => {
          registerHealthHandler()
          await healthHubConnection.invoke("GetHealthCheck");
        });

        healthHubConnection.onclose(() => {
          console.warn("Backend disconnected");
          setHealthy("Unhealthy");
        });

        if (healthHubConnection.state === HubConnectionState.Disconnected) {
          await healthHubConnection.start();
        }

        if (healthHubConnection.state === HubConnectionState.Connected) {
          await healthHubConnection.invoke("GetHealthCheck");
        }

      } catch (err) {
        setHealthy("Unhealthy");
        console.error("SignalR error:", err);
      }
    };

    startConnection();

    return () => {
      healthHubConnection.off("HealthStatus");
    };
  }, []);

  return healthy;
}
