import { useEffect, useRef } from "react";
import * as signalR from "@microsoft/signalr";
import { API_URL } from "./api.js";

// Prijavljuje stranicu na redove koje prati.
// Kad Redis Pub/Sub javi da se neki red promenio, poziva onChange.
export function useQueueUpdates(serviceIds, onChange) {
    // uvek cuvamo najnoviju verziju funkcije, da veza ne mora da se pravi iznova
    const callbackRef = useRef(onChange);
    callbackRef.current = onChange;

    const key = serviceIds.join(",");

    useEffect(() => {
        if (serviceIds.length === 0) return;

        const connection = new signalR.HubConnectionBuilder()
            .withUrl(API_URL + "/hubs/queue")
            .withAutomaticReconnect()
            .build();

        // server salje "QueueChanged" sa ID-jem usluge ciji se red promenio
        connection.on("QueueChanged", (serviceId) => {
            callbackRef.current(serviceId);
        });

        const joinGroups = () =>
            Promise.all(serviceIds.map((id) => connection.invoke("JoinService", String(id))));

        // posle prekida veze ponovo se prijavljujemo na grupe
        connection.onreconnected(joinGroups);

        connection
            .start()
            .then(joinGroups)
            .catch((err) => console.log("SignalR veza nije uspostavljena:", err.message));

        return () => {
            connection.stop();
        };
    }, [key]);
}