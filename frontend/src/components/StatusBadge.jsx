export const STATUS_LABELS = {
    WAITING: "Čeka",
    CALLED: "Pozvan",
    COMPLETED: "Usluženo",
    CANCELLED: "Otkazano",
    SKIPPED: "Preskočen",
};

export default function StatusBadge({ status }) {
    return <span className={"status " + status}>{STATUS_LABELS[status] || status}</span>;
}