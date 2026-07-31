# MultiTasker
MultiTasker is inteded to enable the repair and refit of multiple mechs and vehicles at a time rather than one at a time; this increased capacity is tied to a series of SimGameStats that are created. To add or increase the number of of repairs/refits that can be worked at the same time, other features (i.e. shipUpgrades or events) can set the values for the appropriate SimGameStat(s) and the work queue will react and predict the repair times accordingly.

Heavily borrows from IceRaptor's mods because I liked the structure. Is it overkill for this thing? Probably. Do I care? No, I need the expose and practice.

## Settings
### Terminology
- Workorder - A mech/vehicle repair or refit request from the player
- Worker - the capacity to work on a workorder; i.e. three workers can work on three workorders simutaneously
- Efficiency - the rate at which a given worker can work on a workorder

  - "MaxWorkersCount": 10 - Integer | How many workers are possible
    - On career initiation and save file load, a series of SimGameStats labeled "MT_WORKER_EFF_#" where # is each integer starting at 0 until it reaches a total number of integers equal to MaxWorkersCount
    - "MT_WORKER_EFF_#" represents a worker and its efficiency which is stored as a *float* value >= -1
      - i.e. "MT_WORKER_EFF_0" represents the first (top) position in the mech repair/refit queue, "MT_WORKER_EFF_1" is the second, and so on
      - Each is initialized with a value of -1 which means that it is not active
      - Only values >= 0 will be considered by MultiTasker
      - It is the responsibility of other systems (i.e. shipUpgrades) to set or change these values when necessary
  - "InitialWorker0": 1 - Float | Sets the default value for the first worker on new career or first save load
    - Why you would want something other than 1 is beyond me but here you are
  - "Debug": false - Boolean | Set to True if you want a lot of noise in your logs
  - "Trace": false - Boolean | Set to True if you want a lot of noise in your logs
  - "RehydrateOverride": false - Boolean 
    - This is a debug/repair feature
    - Use if you are loading a save that did not previously have MultiTasker OR if you need to manually set worker values based on what upgrades exist; handy if an upgrade was already purchased before it set the 
    - If true, when loading a save file, MultiTasker will parse through the WorkerEfficiencies array and when it finds matching shipUpgrades, it will **set** the corresponding worker's value
  - "WorkerEfficiencies": Array | defines which shipUpgrades to look for and which workers to update
    - "WorkerID" : 0 - Integer | index of the worker that is affected by this upgrade
    - "UpgradeID": "argo_mechBay1" - string | shipUpgrade ID that should trigger an new value for a worker
    - "BaseEfficiency": 1 - Float | a multiplier against MechTech value when determining how much work is done on an item in the queue


## Goals
- [x] Beg, borrow, and steal some boilerplate to remind myself what all connects together in this world
- [ ] Forsake my .js gods and embrace C#
- [x] Replace hardcoded reliance on two specific upgrades, make them configurable
- [x] Allow for any number of parallel repair tasks ("workers")
- [x] Allow for variable efficiencies for paths >= 1
- [x] Convert to SimGameStats methodology
  - [x] Sob incoherently
  - [x] Remove assumption that worker 0 is always 100% 
