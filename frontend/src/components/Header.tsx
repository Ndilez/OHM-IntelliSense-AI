
import { Bell, Search, UserCircle, ChevronDown } from 'lucide-react'

export default function Header() {
  return (
    <header className="flex h-20 items-center justify-between border-b border-slate-800 bg-slate-950 px-8">
      <div>
        <h2 className="text-xl font-semibold text-white">
          Industrial Overview
        </h2>
        <p className="mt-1 text-xs text-slate-500">
          Equipment intelligence and condition monitoring
        </p>
      </div>

      <div className="flex items-center gap-5">
        <div className="hidden items-center gap-2 rounded-lg border border-slate-800 bg-slate-900 px-3 py-2 md:flex">
          <Search size={17} className="text-slate-500" />
          <input
            type="text"
            placeholder="Search equipment..."
            className="w-44 bg-transparent text-sm text-white outline-none placeholder:text-slate-500"
          />
        </div>

        <button
          type="button"
          aria-label="Notifications"
          className="relative rounded-lg p-2 text-slate-400 hover:bg-slate-900 hover:text-white"
        >
          <Bell size={20} />
          <span className="absolute right-1 top-1 h-2 w-2 rounded-full bg-cyan-400" />
        </button>

        <div className="flex items-center gap-2 border-l border-slate-800 pl-5">
          <UserCircle size={32} className="text-cyan-400" />

          <div className="hidden sm:block">
            <p className="text-sm font-medium text-white">Administrator</p>
            <p className="text-xs text-slate-500">System Operator</p>
          </div>

          <ChevronDown size={15} className="text-slate-500" />
        </div>
      </div>
    </header>
  )
}
