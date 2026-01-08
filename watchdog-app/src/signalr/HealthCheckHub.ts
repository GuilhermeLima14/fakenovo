import * as signalR from "@microsoft/signalr";

export const healthHubConnection = new signalR.HubConnectionBuilder()
  .withUrl(import.meta.env.VITE_BACKEND_URL + "/hubs/health", {
    withCredentials: true
  })
  .withAutomaticReconnect()
  .build();