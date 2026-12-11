export const formatCurrency = (value: number, locales: Intl.LocalesArgument, currency: string) =>
    new Intl.NumberFormat(locales, {
        style: "currency",
        currency: currency
    }).format(value)

export const formatDate = (date: string | Date, locales: Intl.LocalesArgument) => {
    return new Date(date).toLocaleDateString(locales)
}

export const formatDateTime = (date: string | Date, locales: Intl.LocalesArgument) => {
    return new Date(date).toLocaleString(locales)
}

export const formatTime = (time: string | Date) => {
    let hours = 0
    let minutes = 0
    let seconds = 0

    if (typeof time === "string") {
        const parts = time.split(":")
        if (parts.length === 3) {
            hours = parseInt(parts[0], 10)
            minutes = parseInt(parts[1], 10)
            seconds = Math.floor(parseFloat(parts[2]))
        }
    } else if (time instanceof Date) {
        hours = time.getHours()
        minutes = time.getMinutes()
        seconds = time.getSeconds()
    }

    const pad = (n: number) => n.toString().padStart(2, "0")
    return `${pad(hours)}:${pad(minutes)}:${pad(seconds)}`
}

export function downloadJSON(filename: string, data: any[]) {
    const blob = new Blob([JSON.stringify(data, null, 2)], { type: "application/json" })
    const url = URL.createObjectURL(blob)

    const a = document.createElement("a")
    a.href = url
    a.download = `${filename}.json`
    a.click()

    URL.revokeObjectURL(url)
}