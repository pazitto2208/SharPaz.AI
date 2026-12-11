import { createContext, type ReactNode, useState, useEffect, useContext } from "react"

interface ILocalizationContextProps {
    t: Record<string, string>
    localization: string
    supportedLocalizations: string[]
    chooseLocalization: (newLocalization: string) => void
}

export const LocalizationContext = createContext<ILocalizationContextProps | undefined>(undefined)

interface ILocalizationProviderProps {
    children: ReactNode
}

export const LocalizationProvider = ({ children }: ILocalizationProviderProps) => {
    const localizationStorageKey = "@Localization"
    const [loading, setLoading] = useState<boolean>(false)
    const [locales, _setLocales] = useState<string[]>(['en-US'])
    const [localization, setLocalization] = useState<string>('')
    const [t, setT] = useState<Record<string, string>>({})

    useEffect(() => {
        if (loading || locales.length === 0) return
        const storedLocalization = localStorage.getItem(localizationStorageKey)
        if (storedLocalization && locales.includes(storedLocalization)) {
            setLocalization(storedLocalization)
        } else {
            setLocalization(locales[0])
        }

    }, [locales])

    useEffect(() => {
        if (loading || localization === '') return
        localStorage.setItem(localizationStorageKey, localization)
        loadTranslations(localization)
    }, [localization])

    const chooseLocalization = (newLocalization: string) => {
        if (locales.includes(newLocalization) && newLocalization !== localization) {
            setLocalization(newLocalization)
            localStorage.setItem(localizationStorageKey, newLocalization)
        }
    }

    const loadTranslations = async (locale: string) => {
        setLoading(true)
        try {
            const response = await fetch(`/Localization/Translations/${locale}.json`,
                {
                    method: 'GET',
                }
            )
            if (!response.ok) throw new Error()
            const data = await response.json()
            setT(data)
        } catch (error) {
            console.error("Error fetching translations:", error)
        } finally {
            setLoading(false)
        }
    }

    if (loading || localization === '' || Object.keys(t).length === 0) return 

    return (
        <LocalizationContext.Provider
            value={{
                t,
                localization,
                supportedLocalizations: locales,
                chooseLocalization
            }}
        >
            {children}
        </LocalizationContext.Provider>
    )
}

export const useLocalizationContext = () => {
    const context = useContext(LocalizationContext)
    if (!context) {
        throw new Error('useLocalizationContext must be used within LocalizationProvider')
    }
    return context
}