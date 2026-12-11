import { CircularProgress } from "@mui/material"

export default function LoadingPage() {
    return (
        <div
            style={{
                display: 'flex',
                justifyContent: 'center',
                alignItems: 'center',
                flex: 1
            }}
        >
            <CircularProgress />
        </div>
    )
}