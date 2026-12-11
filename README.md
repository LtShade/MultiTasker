# MultiTasker
MultiTasker is inteded to enable the repair and refit of multiple mechs and vehicles at a time rather than one at a time; this increased capacity is tied to a series of SimGameStats that are created. To add or increase the number of of repairs/refits that can be worked at the same time, other features (i.e. shipUpgrades or events) can set the values for the appropriate SimGameStat(s) and the work queue will react and predict the repair times accordingly.

Heavily borrows from IceRaptor's mods because I liked the structure. Is it overkill for this thing? Probably. Do I care? No, I need the expose and practice.

## Settings
### Terminology
- Work order - A mech/vehicle repair or refit request from the player
- Worker - the capacity to work on a work order; i.e. three workers can work on three work orders simutaneously
- Efficiency - the rate at which a given worker can work on a work order

  - "MaxWorkersCount": 5 - Integer | How many workers are possible
    - On career initiation and save file load, a series of SimGameStats labeled "MT_WORKER_PURCH_#","MT_WORKER_ACTIVE_#", and "MT_WORKER_EFF_#" where # is each integer starting at 0 until it reaches a total number of integers equal to MaxWorkersCount
    - "MT_WORKER_EFF_#" represents a worker and its efficiency which is stored as a *float* value >= 0
      - i.e. "MT_WORKER_EFF_0" represents the first (top) position in the mech repair/refit queue, "MT_WORKER_EFF_1" is the second, and so on
      - Each is initialized with a value of 0
      - It is the responsibility of other systems (i.e. shipUpgrades) to set or change these values when necessary
        - MT_WORKER_ACTIVE_# must be set to 1 to allow that worker to work on work orders.
        - e.g. MT_WORKER_EFF_1 is set to 0.5; MT will NOT allow work to be done on the second work queue position until MT_WORKER_ACTIVE_1 is set to 1.

  - "InitialWorker0": 1 - Float | Sets the default value for the first worker on new career or first save load
    - Why you would want something other than 1 is beyond me but here you are
  - "Debug": false - Boolean | Set to True if you want a lot of noise in your logs
  - "Trace": false - Boolean | Set to True if you want a lot of noise in your logs
  - "RehydrateOverride": false - Boolean !!EXPERIMENTAL!!
    - Broken in 0.2.0
    - This is a debug/repair feature
    - Use if you are loading a save that did not previously have MultiTasker OR if you need to manually set worker values based on what upgrades exist; handy if an upgrade was already purchased before it set the stat
    - If true, when loading a save file, MultiTasker will parse through the WorkerEfficiencies array and when it finds matching shipUpgrades, it will **set** the corresponding worker's value
  - "WorkerEfficiencies": Array | defines which shipUpgrades to look for and which workers to update
    - "WorkerID" : 0 - Integer | index of the worker that is affected by this upgrade
    - "UpgradeID": "argo_mechBay1" - string | shipUpgrade ID that should trigger an new value for a worker
    - "BaseEfficiency": 1 - Float | a multiplier against MechTech value when determining how much work is done on an item in the queue

### simGameStatDesc
These files are used for describing the company stats made by MT, particularly in UI components. 0-4 are included as examples to match with a "MaxWorkersCount": 5 setting. A higher setting will require additional SimGameStatDesc files accordingly. MT_WORKER_PURCH_# and MT_WORKER_ACTIVE_# are stats that handle where a Worker has been Purchased or should be Active (working on work orders). These do not need to be visible to the player; they simply are helpful stats to use as triggers or to change based on events or upgrades.

### Company Stats Review
Multiple stats are made where # denotes index-0 position of work order queue; e.g. 0 equates to the first position, 1 equates to the second, and so on.
- MT_WORKER_PURCH_#
  - This worker has been purchased via an upgrade or event
  - Type: INT32
  - Default: 0
    - MT_WORKER_PURCH_0 defaults to 1 as it reflects default game behavior
- MT_WORKER_ACTIVE_#
  - This worker is currently allowed to work on work orders
  - Type: INT32
  - Default: 0
    - MT_WORKER_ACTIVE_0 defaults to 1 as it reflects default game behavior
  - Setting to 1 will enable and 0 will disable the worker
- MT_WORKER_EFF_#
  - Efficiency rate of this worker expressed as a float
  - TYPE: FLOAT
  - Default: 0
    - MT_WORKER_ACTIVE_0 defaults to 1 as it reflects default game behavior

## Goals
- [x] Beg, borrow, and steal some boilerplate to remind myself what all connects together in this world
- [ ] Forsake my .js gods and embrace C#
- [x] Replace hardcoded reliance on two specific upgrades, make them configurable
- [x] Allow for any number of parallel repair tasks ("workers")
- [x] Allow for variable efficiencies for paths >= 1
- [x] Convert to SimGameStats methodology
  - [x] Sob incoherently
  - [x] Remove assumption that worker 0 is always 100% 
